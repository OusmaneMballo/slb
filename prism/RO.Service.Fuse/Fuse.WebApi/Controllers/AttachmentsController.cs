using System.Data;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.FileStorage;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Controllers;

[ApiController]
[Route("api")]
public class AttachmentsController : ApiControllerBase
{
    private readonly IRepository<Attachment> _attachmentRepository;
    private readonly IRepository<Plugin> _pluginRepository;
    private readonly IFileStorageService _service;

    public AttachmentsController(IRepository<Attachment> attachmentRepository, IRepository<Plugin> pluginRepository, IFileStorageService service)
    {
        _attachmentRepository = attachmentRepository;
        _pluginRepository = pluginRepository;
        _service = service;
    }

    [HttpPost("attachment/{parentId}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Attachment[]))]
    [Authorize(Roles =$"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}" )]
    public async Task<IActionResult> Upload(string parentId, List<IFormFile> files, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(parentId))
            return BadRequestProblemResult("Invalid parentId");

        var plugin = await _pluginRepository.Get(parentId, cancellationToken);
        if (plugin == null)
            return BadRequestProblemResult("Parent not found");

        if (files.Any(f => string.IsNullOrWhiteSpace(f.FileName)))
            return BadRequestProblemResult("FileName is missing");

        var currentUser = GetCurrentUser();
        var attachments = new List<Attachment>(files.Count);
        foreach (var formFile in files)
        {
            await using var stream = formFile.OpenReadStream();
            var fileId = await _service.Upload(FileStorageContainers.PluginRegistrationFiles, formFile.FileName, stream, cancellationToken);

            var attachment = new Attachment()
            {
                ParentId = plugin.Id,
                FileId = fileId,
                Length = stream.Length,
                Name = formFile.FileName,

                CreatedBy = currentUser,
                CreatedDate = DateTime.UtcNow,
            };

            var result = await _attachmentRepository.Create(attachment, cancellationToken);
            attachments.Add(result);
        }

        return Ok(attachments);
    }

    [HttpGet("attachment/{id}/download")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(FileStreamResult))]
    public async Task<IActionResult> Download(string id, CancellationToken cancellationToken = default)
    {
        var attachment = await _attachmentRepository.Get(id, cancellationToken);
        if (attachment == null)
            return NotFound();

        var response = await _service.Download(FileStorageContainers.PluginRegistrationFiles, attachment.FileId, cancellationToken);
        if (response == null)
            return NotFound();

        await using var responseStream = response.Content;
        return File(responseStream, "application/octet-stream", response.FileName);
    }

    [HttpGet("attachment/{id}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Attachment))]
    public async Task<IActionResult> GetAttachment(string id, CancellationToken cancellationToken = default)
    {
        var attachment = await _attachmentRepository.Get(id, cancellationToken);
        if (attachment == null)
            return NotFound();
        return Ok(attachment);
    }

    [HttpDelete("attachment/{id}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Authorize(Roles = $"{WellKnownUserRoles.Admin}, {WellKnownUserRoles.Dev}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            return BadRequestProblemResult($"{nameof(id)} cannot be null or empty");

        var entry = await _attachmentRepository.Get(id, cancellationToken);
        if (entry == null)
            return NotFound();

        if (entry.DeletedDate.HasValue)
            return Ok();

        await _service.Delete(FileStorageContainers.PluginRegistrationFiles, entry.FileId, cancellationToken);

        entry.DeletedBy = GetCurrentUser();
        entry.DeletedDate = DateTime.UtcNow;
        await _attachmentRepository.Update(entry, cancellationToken);

        return Ok();
    }

    [HttpGet("attachments/{parentId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Attachment[]))]
    public IActionResult GetAttachmentList(string parentId) => GetAttachmentList(parentId, false);

    [HttpGet("attachments/{parentId}/{showAll:bool}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Attachment[]))]
    public IActionResult GetAttachmentList(string parentId, bool showAll)
    {
        var attachments = _attachmentRepository.Query().Where(a => a.ParentId == parentId);
        if (!showAll)
            attachments = attachments.Where(a => !a.DeletedDate.HasValue);

        return Ok(attachments.ToArray());
    }
}
