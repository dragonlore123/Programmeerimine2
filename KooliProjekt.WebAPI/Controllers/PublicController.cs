using System.Threading.Tasks;
using KooliProjekt.Application.Features.Products;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace KooliProjekt.WebAPI.Controllers
{
    // Lõppkasutaja (poe kliendi) API. Kõik toimingud peale registreerimise vajavad sisselogimist
    // ja näevad ning muudavad ainult käesoleva kasutaja andmeid.
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Konto

        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpGet("MyProfile")]
        public async Task<IActionResult> MyProfile()
        {
            var result = await _mediator.Send(new MyProfileQuery());
            return Result(result);
        }

        [HttpPost("ChangeMyPassword")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangeMyPasswordCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        // Pood

        [HttpGet("Categories")]
        public async Task<IActionResult> Categories()
        {
            var result = await _mediator.Send(new ShopCategoriesQuery());
            return Result(result);
        }

        [HttpGet("Products")]
        public async Task<IActionResult> Products([FromQuery] ShopProductsQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("Product")]
        public async Task<IActionResult> Product([FromQuery] ShopProductQuery query)
        {
            if (query == null || query.Id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("Products/{productId}/Photos")]
        public async Task<IActionResult> ProductPhotos(int productId)
        {
            var result = await _mediator.Send(new ListFilesQuery(productId));
            return Result(result);
        }

        [HttpGet("Products/{productId}/Photos/{fileName}")]
        public async Task<IActionResult> ProductPhoto(int productId, string fileName)
        {
            var result = await _mediator.Send(new GetFileCommand { ProductId = productId, FileName = fileName });
            if (result.HasErrors)
            {
                return Result(result);
            }

            if (result.Value == null)
            {
                return NotFound();
            }

            if (!new FileExtensionContentTypeProvider().TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            return File(result.Value, contentType);
        }

        // Ostukorv

        [HttpGet("MyCart")]
        public async Task<IActionResult> MyCart()
        {
            var result = await _mediator.Send(new MyCartQuery());
            return Result(result);
        }

        [HttpPost("AddToCart")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpPost("ChangeCartItem")]
        public async Task<IActionResult> ChangeCartItem([FromBody] ChangeCartItemCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        [HttpDelete("EmptyMyCart")]
        public async Task<IActionResult> EmptyMyCart()
        {
            var result = await _mediator.Send(new EmptyMyCartCommand());
            return Result(result);
        }

        [HttpPost("Checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutCommand command)
        {
            var result = await _mediator.Send(command);
            return Result(result);
        }

        // Tellimuste ajalugu

        [HttpGet("MyOrders")]
        public async Task<IActionResult> MyOrders([FromQuery] MyOrdersQuery query)
        {
            var result = await _mediator.Send(query);
            return Result(result);
        }

        [HttpGet("MyOrder")]
        public async Task<IActionResult> MyOrder([FromQuery] MyOrderQuery query)
        {
            if (query == null || query.Id <= 0)
            {
                return NotFound();
            }

            var result = await _mediator.Send(query);
            return Result(result);
        }
    }
}
