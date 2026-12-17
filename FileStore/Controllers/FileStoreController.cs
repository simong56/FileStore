using FileStore.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FileStore.Controllers;

[Route("files")]
[ApiController]
public class FileStoreController : ControllerBase
{
    private readonly IStore _store;

    public FileStoreController(IStore store)
    {
        _store = store;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile formFile)
    {
        var up = await _store.UploadAsync(formFile);
        if (up == null) return StatusCode(404, new { message = up });
        return Ok(new { message = up });
    }

    [HttpGet("download")]
    public async Task<IActionResult> Download(Guid id)
    {
        var down = await _store.DownloadAsync(id) as Models.File;
        if (down == null) return StatusCode(404, new { message = down });
        return File(down.FileData!, down.ContentType!, down.FileName!);
    }

    [HttpGet("getall")]
    public async Task<IActionResult> GetAll()
    {
        var files = await _store.GetAllAsync();
        if (files == null) return StatusCode(404, new { message = files });
        return Ok(files);
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update(Guid id, IFormFile formFile)
    {
        var upd = await _store.UpdateAsync(id, formFile);
        if (upd == null || upd.Equals("Nincs találat")) return StatusCode(404, new { message = upd });
        return Ok(new { message = upd });
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var del = await _store.DeleteAsync(id);
        if (del == null || del.Equals("Nincs találat")) return StatusCode(404, new { message = del });
        return Ok(new { message = del });
    }
}