using Microsoft.AspNetCore.Mvc;
using Slb.Planck.PluginName.Messages;
using Slb.Planck.PluginName.Services;
#if (includeDB)
using PluginName.Repository.Domains;
using Slb.Planck.PluginName.Messages;
using Slb.Planck.PluginName.Services;
#endif

namespace Slb.Planck.PluginName.Controllers
{
	[ApiController]
	[Route("api/v1/pluginname")]
	public class PluginController : ControllerBase
	{
        private readonly IMessageService _messageService;
#if (includeDB)
		private readonly IItemService _itemService;

		public PluginController(IMessageService messageService, IItemService itemService)
		{
			_itemService = itemService;
			_messageService = messageService;
		}
#else
        public PluginController(IMessageService messageService)
		{ 
			_messageService = messageService;
		}
#endif

        [HttpGet("message")]
		public ActionResult<GetMessageResponse> GetMessage()
		{
			var messageResponse = new GetMessageResponse() { Message = _messageService.GetMessage() };
			return Ok(messageResponse);
		}
	#if (includeDB) 

		[HttpPost("Item")]
		public ActionResult<CreateItemResponse> CreateItem(CreateItemRequest request)
		{
			try
			{
				_itemService.AddItem(request);
				return Ok(new CreateItemResponse());
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpPost("items")]
		public ActionResult<ListItemResponse> GetItems(ListItemRequest request)
		{
			try
			{
				return Ok(_itemService.GetItems(request));
			}
			catch (Exception ex)
			{
				return BadRequest($"{ex.Message}");
			}
		}
	#endif
    }
}