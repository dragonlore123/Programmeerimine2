#!/usr/bin/env bash
# API läbimängimine: käivitab päringud töötava rakenduse vastu ja kontrollib vastuseid.
# Kasutus: tests/api-test.sh [host]   (vaikimisi http://localhost:5086)

set -u
HOST="${1:-http://localhost:5086}"
API="$HOST/api"
FAILED=0
TMP=$(mktemp -d)

ok()   { echo "  OK   $1"; }
fail() { echo "  VIGA $1"; FAILED=1; }

TOKEN=""   # käesoleva kasutaja JWT; tühi = sisse logimata

auth() { [ -n "$TOKEN" ] && echo "Authorization: Bearer $TOKEN" || echo "X-No-Auth: 1"; }

# req METHOD URL [JSON] -> kirjutab vastuse faili $TMP/body, tagastab HTTP koodi
req() {
  local method=$1 url=$2 data=${3:-}
  if [ -n "$data" ]; then
    curl -s -o "$TMP/body" -w '%{http_code}' -X "$method" -H "$(auth)" -H 'Content-Type: application/json' -d "$data" "$url"
  else
    curl -s -o "$TMP/body" -w '%{http_code}' -X "$method" -H "$(auth)" "$url"
  fi
}

# login KASUTAJA PAROOL -> trükib tokeni
login() {
  curl -s -X POST -H 'Content-Type: application/json' -d "{\"userName\":\"$1\",\"password\":\"$2\"}" "$API/Auth/Authenticate" | jq -r '.value // empty'
}

# JWT keskmise osa (payload) dekodeerimine
jwt_payload() {
  local p; p=$(echo "$1" | cut -d. -f2 | tr '_-' '/+'); while [ $(( ${#p} % 4 )) -ne 0 ]; do p="$p="; done
  echo "$p" | base64 -d 2>/dev/null
}

expect_code() { # nimi oodatud tegelik
  if [ "$3" = "$2" ]; then ok "$1 ($3)"; else fail "$1: oodati $2, saadi $3"; cat "$TMP/body"; echo; fi
}

expect_eq() { # nimi oodatud tegelik
  if [ "$3" = "$2" ]; then ok "$1 = $3"; else fail "$1: oodati $2, saadi $3"; fi
}

echo "== Swagger"
expect_code "swagger.json" 200 "$(req GET "$HOST/swagger/v1/swagger.json")"

echo "== Autentimine (JWT)"
expect_code "sisse logimata päring" 401 "$(req GET "$API/Categories/List/1/10")"
expect_code "vale parool" 400 "$(req POST "$API/Auth/Authenticate" '{"userName":"admin","password":"vale"}')"
ADMIN_TOKEN=$(login admin 'Admin123!')
USER_TOKEN=$(login kasutaja 'Kasutaja123!')
[ -n "$ADMIN_TOKEN" ] && ok "admin sai tokeni" || fail "admin ei saanud tokenit"
[ -n "$USER_TOKEN" ] && ok "kasutaja sai tokeni" || fail "kasutaja ei saanud tokenit"
ROLE_CLAIM='http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
expect_eq "admini tokenis roll" "Admin" "$(jwt_payload "$ADMIN_TOKEN" | jq -r --arg r "$ROLE_CLAIM" '.[$r] // .role // "puudub"')"
expect_eq "kasutaja tokenis roll" "puudub" "$(jwt_payload "$USER_TOKEN" | jq -r --arg r "$ROLE_CLAIM" '.[$r] // .role // "puudub"')"
TOKEN=$USER_TOKEN
expect_code "tavakasutaja admini API-s" 403 "$(req GET "$API/Categories/List/1/10")"
TOKEN=$ADMIN_TOKEN

echo "== Testandmed (SeedData)"
req GET "$API/Categories/List/1/10" >/dev/null
expect_eq "kategooriate arv" 36 "$(jq '.value.rowCount' "$TMP/body")"
expect_eq "lehekülgi (10 kaupa)" 4 "$(jq '.value.pageCount' "$TMP/body")"
req GET "$API/Products/List/1/10" >/dev/null
expect_eq "toodete arv" 72 "$(jq '.value.rowCount' "$TMP/body")"
req GET "$API/Products/List/1/10?categoryId=1" >/dev/null
expect_eq "tooteid kategoorias 1" 2 "$(jq '.value.rowCount' "$TMP/body")"
req GET "$API/Orders/List/1/10" >/dev/null
expect_eq "tellimuste arv" 40 "$(jq '.value.rowCount' "$TMP/body")"
req GET "$API/Orders/List/1/50?status=Shipped" >/dev/null
expect_eq "saadetud tellimusi" 25 "$(jq '.value.rowCount' "$TMP/body")"

echo "== Filtrid"
rows() { jq '.value.rowCount' "$TMP/body"; }
# Kategooriad: erijuht IsEmpty ja vahemik
req GET "$API/Categories/List/1/100?isEmpty=true" >/dev/null; EMPTY_CATS=$(rows)
req GET "$API/Categories/List/1/100?isEmpty=false" >/dev/null; FULL_CATS=$(rows)
expect_eq "tühjad + tootega kategooriad" 36 "$((EMPTY_CATS + FULL_CATS))"
req GET "$API/Categories/List/1/100?minProductCount=2" >/dev/null
expect_eq "kategooriad, kus vähemalt 2 toodet (kõigil vähemalt 2)" "true" "$(jq '[.value.results[].productCount >= 2] | all' "$TMP/body")"
expect_code "kategooriad: vale vahemik" 200 "$(req GET "$API/Categories/List/1/10?minProductCount=5&maxProductCount=1")"
expect_eq "vale vahemiku tulemusi" 0 "$(rows)"
req GET "$API/Categories/List/1/10?isEmpty=true&minProductCount=1" >/dev/null
expect_eq "tühi kategooria vähemalt 1 tootega" 0 "$(rows)"
expect_code "negatiivne toodete arv" 400 "$(req GET "$API/Categories/List/1/10?minProductCount=-1")"
# Tooted: kindel väärtus, hinnavahemik ja erijuht IsOrdered
req GET "$API/Products/List/1/100?minPrice=10&maxPrice=100" >/dev/null
expect_eq "hinnad vahemikus 10-100" "true" "$(jq '[.value.results[].price | (. >= 10 and . <= 100)] | all' "$TMP/body")"
req GET "$API/Products/List/1/100?isOrdered=true" >/dev/null; ORDERED=$(rows)
req GET "$API/Products/List/1/100?isOrdered=false" >/dev/null; NOT_ORDERED=$(rows)
expect_eq "tellitud + tellimata tooted" 72 "$((ORDERED + NOT_ORDERED))"
req GET "$API/Products/List/1/100?categoryId=1&name=a" >/dev/null
[ "$(rows)" -le 2 ] && ok "kategooria + nime filter koos ($(rows))" || fail "kategooria + nime filter andis liiga palju"
req GET "$API/Products/List/1/10?minPrice=500&maxPrice=100" >/dev/null
expect_eq "tooted: vale hinnavahemik" 0 "$(rows)"
expect_eq "tooted: tühi tulemuste nimekiri" 0 "$(jq '.value.results | length' "$TMP/body")"
expect_code "negatiivne hind" 400 "$(req GET "$API/Products/List/1/10?minPrice=-1")"
# Tellimused: staatus, kuupäevad, summa, kasutaja ja erijuht IsEmpty
req GET "$API/Orders/List/1/100?dateFrom=2000-01-01&dateTo=2100-12-31" >/dev/null
expect_eq "tellimused laias kuupäevavahemikus" 40 "$(rows)"
req GET "$API/Orders/List/1/100?dateFrom=2100-01-01" >/dev/null
expect_eq "tulevikus tellimusi" 0 "$(rows)"
req GET "$API/Orders/List/1/100?hasUser=true" >/dev/null; WITH_USER=$(rows)
req GET "$API/Orders/List/1/100?hasUser=false" >/dev/null; NO_USER=$(rows)
expect_eq "kasutajaga + kasutajata tellimused" 40 "$((WITH_USER + NO_USER))"
req GET "$API/Orders/List/1/100?minTotal=100" >/dev/null
expect_eq "summa vähemalt 100" "true" "$(jq '[.value.results[].total >= 100] | all' "$TMP/body")"
req GET "$API/Orders/List/1/100?status=Shipped&minTotal=0" >/dev/null
expect_eq "saadetud tellimused summafiltriga" 25 "$(rows)"
req GET "$API/Orders/List/1/10?dateFrom=2026-12-31&dateTo=2026-01-01" >/dev/null
expect_eq "tellimused: vale kuupäevavahemik" 0 "$(rows)"
req GET "$API/Orders/List/1/10?minTotal=500&maxTotal=100" >/dev/null
expect_eq "tellimused: vale summavahemik" 0 "$(rows)"
req GET "$API/Orders/List/1/10?isEmpty=true&minTotal=1" >/dev/null
expect_eq "tühi tellimus summaga" 0 "$(rows)"
req GET "$API/Orders/List/1/10?userId=1&hasUser=false" >/dev/null
expect_eq "kindla kasutaja kasutajata tellimused" 0 "$(rows)"
# Tellimuste read: kogus ja ühikuhind
req GET "$API/OrderItems/List/1/100?minQuantity=2" >/dev/null
expect_eq "read kogusega vähemalt 2" "true" "$(jq '[.value.results[].quantity >= 2] | all' "$TMP/body")"
req GET "$API/OrderItems/List/1/10?minQuantity=5&maxQuantity=1" >/dev/null
expect_eq "read: vale koguse vahemik" 0 "$(rows)"
req GET "$API/OrderItems/List/1/10?minUnitPrice=100&maxUnitPrice=10" >/dev/null
expect_eq "read: vale hinnavahemik" 0 "$(rows)"
# Kasutajad: IsAdmin, tellimuste arv ja erijuht HasOrders
req GET "$API/Users/List/1/100" >/dev/null; ALL_USERS=$(rows)
req GET "$API/Users/List/1/100?hasOrders=true" >/dev/null; BUYERS=$(rows)
req GET "$API/Users/List/1/100?hasOrders=false" >/dev/null; NON_BUYERS=$(rows)
expect_eq "tellimustega + tellimusteta kasutajad" "$ALL_USERS" "$((BUYERS + NON_BUYERS))"
req GET "$API/Users/List/1/10?isAdmin=true&userName=admin" >/dev/null
expect_eq "admin kasutajanimega admin" 1 "$(rows)"
req GET "$API/Users/List/1/10?minOrderCount=3&maxOrderCount=1" >/dev/null
expect_eq "kasutajad: vale vahemik" 0 "$(rows)"
req GET "$API/Users/List/1/10?hasOrders=false&minOrderCount=1" >/dev/null
expect_eq "tellimusteta kasutaja vähemalt 1 tellimusega" 0 "$(rows)"
# Avalik pood
req GET "$API/Public/Products?minPrice=500&maxPrice=100" >/dev/null
expect_eq "pood: vale hinnavahemik" 0 "$(rows)"
req GET "$API/Public/Products?maxPrice=50&pageSize=100" >/dev/null
expect_eq "pood: hind kuni 50" "true" "$(jq '[.value.results[].price <= 50] | all' "$TMP/body")"

echo "== Get ja NotFound"
expect_code "tellimus 1" 200 "$(req GET "$API/Orders/Get?Id=1")"
ITEMS=$(jq '.value.items | length' "$TMP/body")
[ "$ITEMS" -ge 1 ] && ok "tellimusel 1 on ridu: $ITEMS" || fail "tellimusel 1 pole ridu"
expect_code "olematu tellimus" 404 "$(req GET "$API/Orders/Get?Id=9999")"
expect_code "Id=0" 404 "$(req GET "$API/Products/Get?Id=0")"

echo "== Valideerimine"
expect_code "vigane toode" 400 "$(req POST "$API/Products/Save" '{"id":0,"name":"","price":-5,"categoryId":9999}')"
expect_eq "toote veateateid" 3 "$(jq '.propertyErrors | length' "$TMP/body")"
expect_code "kategooria kustutamine, millel on tooted" 400 "$(req DELETE "$API/Categories/Delete" '{"id":1}')"
expect_code "uus kategooria" 200 "$(req POST "$API/Categories/Save" '{"id":0,"name":"Testkategooria"}')"
expect_code "sama nimega kategooria" 400 "$(req POST "$API/Categories/Save" '{"id":0,"name":"Testkategooria"}')"
req GET "$API/Categories/List/1/10?name=Testkategooria" >/dev/null
CAT_ID=$(jq '.value.results[0].id' "$TMP/body")
expect_code "tühja kategooria kustutamine" 200 "$(req DELETE "$API/Categories/Delete" "{\"id\":$CAT_ID}")"

echo "== Tellimuse elutsükkel"
ORDER='"customerName":"Test Klient","customerEmail":"test@example.com","shippingAddress":"Pärnu mnt 1, Tallinn"'
expect_code "uus tellimus" 200 "$(req POST "$API/Orders/Save" "{\"id\":0,$ORDER,\"status\":\"New\"}")"
ORDER_ID=$(jq '.value' "$TMP/body")
expect_code "tühja tellimuse makstuks märkimine" 400 "$(req POST "$API/Orders/Save" "{\"id\":$ORDER_ID,$ORDER,\"status\":\"Paid\"}")"
expect_code "rida tellimusele" 200 "$(req POST "$API/OrderItems/Save" "{\"id\":0,\"orderId\":$ORDER_ID,\"productId\":5,\"quantity\":2}")"
expect_code "sama toode teist korda" 400 "$(req POST "$API/OrderItems/Save" "{\"id\":0,\"orderId\":$ORDER_ID,\"productId\":5,\"quantity\":1}")"
expect_code "kogus 0" 400 "$(req POST "$API/OrderItems/Save" "{\"id\":0,\"orderId\":$ORDER_ID,\"productId\":6,\"quantity\":0}")"
req GET "$API/Products/Get?Id=5" >/dev/null
PRICE=$(jq '.value.price' "$TMP/body")
req GET "$API/Orders/Get?Id=$ORDER_ID" >/dev/null
expect_eq "rea hind = toote hind" "$PRICE" "$(jq '.value.items[0].unitPrice' "$TMP/body")"
expect_eq "tellimuse summa = 2 x hind" true "$(jq "(.value.items | map(.lineTotal) | add) == ($PRICE * 2)" "$TMP/body")"
expect_code "makstuks" 200 "$(req POST "$API/Orders/Save" "{\"id\":$ORDER_ID,$ORDER,\"status\":\"Paid\"}")"
expect_code "staatus tagasi New" 400 "$(req POST "$API/Orders/Save" "{\"id\":$ORDER_ID,$ORDER,\"status\":\"New\"}")"
expect_code "makstud tellimuse kustutamine" 400 "$(req DELETE "$API/Orders/Delete" "{\"id\":$ORDER_ID}")"
expect_code "makstud tellimusele rida" 400 "$(req POST "$API/OrderItems/Save" "{\"id\":0,\"orderId\":$ORDER_ID,\"productId\":6,\"quantity\":1}")"

echo "== Toote pildid"
printf '\x89PNG\r\n\x1a\ntest' > "$TMP/pilt.png"
printf 'MZ' > "$TMP/viirus.exe"
CODE=$(curl -s -o "$TMP/body" -w '%{http_code}' -H "$(auth)" -F "file=@$TMP/pilt.png" "$API/Products/1/Files")
expect_code "pildi üleslaadimine" 200 "$CODE"
FILE=$(jq -r '.value' "$TMP/body")
req GET "$API/Products/1/Files" >/dev/null
expect_eq "pilte tootel 1" 1 "$(jq '.value | length' "$TMP/body")"
expect_code "pildi allalaadimine" 200 "$(req GET "$API/Products/1/Files/$FILE")"
CODE=$(curl -s -o "$TMP/body" -w '%{http_code}' -H "$(auth)" -F "file=@$TMP/viirus.exe" "$API/Products/1/Files")
expect_code ".exe fail" 400 "$CODE"
expect_code "pildi kustutamine" 200 "$(req DELETE "$API/Products/1/Files/$FILE")"
expect_code "kustutatud pilt" 404 "$(req GET "$API/Products/1/Files/$FILE")"

echo "== Kasutajad (admin)"
req GET "$API/Users/List/1/10" >/dev/null
USERS=$(jq '.value.rowCount' "$TMP/body")
[ "$USERS" -ge 35 ] && ok "kasutajaid andmebaasis: $USERS" || fail "kasutajaid liiga vähe: $USERS"
expect_code "sama kasutajanimi" 400 "$(req POST "$API/Users/Save" '{"id":0,"userName":"kasutaja","password":"Parool123!","isAdmin":false}')"

echo "== Avalik API: kasutaja konto"
TOKEN=""
expect_code "registreerimine" 200 "$(req POST "$API/Public/Register" '{"userName":"testklient","password":"Testklient1!"}')"
expect_code "sama nimega registreerimine" 400 "$(req POST "$API/Public/Register" '{"userName":"testklient","password":"Testklient1!"}')"
expect_code "liiga lühike parool" 400 "$(req POST "$API/Public/Register" '{"userName":"teine","password":"lyhike"}')"
CLIENT_TOKEN=$(login testklient 'Testklient1!')
[ -n "$CLIENT_TOKEN" ] && ok "uus klient logis sisse" || fail "uus klient ei saanud sisse logida"
TOKEN=$CLIENT_TOKEN
expect_code "uus klient admini API-s" 403 "$(req GET "$API/Orders/List/1/10")"
expect_code "minu profiil" 200 "$(req GET "$API/Public/MyProfile")"
expect_eq "profiili kasutajanimi" "testklient" "$(jq -r '.value.userName' "$TMP/body")"
expect_eq "profiil ei ole admin" "false" "$(jq -r '.value.isAdmin' "$TMP/body")"

echo "== Avalik API: pood ja ostukorv"
expect_code "kategooriad" 200 "$(req GET "$API/Public/Categories")"
expect_code "toodete otsing" 200 "$(req GET "$API/Public/Products?search=Logitech")"
FOUND=$(jq '.value.rowCount' "$TMP/body"); [ "$FOUND" -ge 1 ] && ok "otsing leidis tooteid: $FOUND" || fail "otsing ei leidnud tooteid"
expect_code "tühi ostukorv" 200 "$(req GET "$API/Public/MyCart")"
expect_eq "tühja korvi ridu" 0 "$(jq '.value.items | length' "$TMP/body")"
expect_code "vormistamine tühja korviga" 400 "$(req POST "$API/Public/Checkout" '{"customerName":"Test Klient","customerEmail":"test@example.com","shippingAddress":"Pärnu mnt 1, Tallinn"}')"
expect_code "lisa korvi" 200 "$(req POST "$API/Public/AddToCart" '{"productId":5,"quantity":2}')"
CART_ID=$(jq '.value.id' "$TMP/body")
expect_code "sama toode uuesti korvi" 200 "$(req POST "$API/Public/AddToCart" '{"productId":5,"quantity":1}')"
expect_eq "korvis ridu" 1 "$(jq '.value.items | length' "$TMP/body")"
expect_eq "toote kogus korvis" 3 "$(jq '.value.items[0].quantity' "$TMP/body")"
expect_code "olematu toode" 400 "$(req POST "$API/Public/AddToCart" '{"productId":99999,"quantity":1}')"
expect_code "teine toode korvi" 200 "$(req POST "$API/Public/AddToCart" '{"productId":6,"quantity":1}')"
expect_code "toote eemaldamine (kogus 0)" 200 "$(req POST "$API/Public/ChangeCartItem" '{"productId":6,"quantity":0}')"
expect_eq "korvis ridu pärast eemaldamist" 1 "$(jq '.value.items | length' "$TMP/body")"
expect_code "korvis puuduva toote muutmine" 400 "$(req POST "$API/Public/ChangeCartItem" '{"productId":7,"quantity":2}')"
expect_code "vigane e-post" 400 "$(req POST "$API/Public/Checkout" '{"customerName":"Test Klient","customerEmail":"vigane","shippingAddress":"Pärnu mnt 1, Tallinn"}')"
expect_code "tellimuse vormistamine" 200 "$(req POST "$API/Public/Checkout" '{"customerName":"Test Klient","customerEmail":"test@example.com","shippingAddress":"Pärnu mnt 1, Tallinn"}')"
expect_eq "tellimuse staatus" "Paid" "$(jq -r '.value.status' "$TMP/body")"
expect_eq "tellimus on sama korv" "$CART_ID" "$(jq '.value.id' "$TMP/body")"
expect_code "minu tellimused" 200 "$(req GET "$API/Public/MyOrders")"
expect_eq "kliendi tellimusi" 1 "$(jq '.value.rowCount' "$TMP/body")"
expect_code "minu tellimus" 200 "$(req GET "$API/Public/MyOrder?Id=$CART_ID")"
req GET "$API/Public/MyOrders?status=New" >/dev/null
expect_eq "minu tellimused staatusega New (ostukorv)" 0 "$(jq '.value.rowCount' "$TMP/body")"
req GET "$API/Public/MyOrders?status=Paid&dateFrom=2000-01-01" >/dev/null
expect_eq "minu makstud tellimused" 1 "$(jq '.value.rowCount' "$TMP/body")"
req GET "$API/Public/MyOrders?dateFrom=2026-12-31&dateTo=2026-01-01" >/dev/null
expect_eq "minu tellimused: vale vahemik" 0 "$(jq '.value.rowCount' "$TMP/body")"
expect_code "vale praegune parool" 400 "$(req POST "$API/Public/ChangeMyPassword" '{"currentPassword":"vale","newPassword":"Uusparool1!"}')"

echo "== Avalik API: teise kasutaja andmed"
TOKEN=$USER_TOKEN
expect_code "kasutaja: minu tellimused" 200 "$(req GET "$API/Public/MyOrders")"
expect_eq "kasutaja tellimusi" 3 "$(jq '.value.rowCount' "$TMP/body")"
OWN=$(jq '.value.results[0].id' "$TMP/body")
expect_code "kasutaja: oma tellimus" 200 "$(req GET "$API/Public/MyOrder?Id=$OWN")"
expect_code "kasutaja: teise kliendi tellimus" 404 "$(req GET "$API/Public/MyOrder?Id=$CART_ID")"
expect_code "kasutaja: tühjenda oma korv" 200 "$(req DELETE "$API/Public/EmptyMyCart")"
TOKEN=$CLIENT_TOKEN
expect_code "klient: teise kasutaja tellimus" 404 "$(req GET "$API/Public/MyOrder?Id=$OWN")"
expect_code "klient: tellimus alles pärast teise korvi tühjendamist" 200 "$(req GET "$API/Public/MyOrder?Id=$CART_ID")"
TOKEN=$ADMIN_TOKEN
expect_code "admin näeb kliendi tellimust" 200 "$(req GET "$API/Orders/Get?Id=$CART_ID")"
expect_eq "tellimuse omanik" "testklient" "$(jq -r '.value.userName' "$TMP/body")"

rm -rf "$TMP"
echo
if [ $FAILED -eq 0 ]; then echo "Kõik kontrollid läbitud."; else echo "Mõni kontroll ebaõnnestus."; fi
exit $FAILED
