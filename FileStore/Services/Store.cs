using FileStore.Models;
using FileStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FileStore.Services;

public class Store : IStore
{
    private readonly FileStoreContext _context;
    private readonly MemoryStream _memoryStream;

    public Store(FileStoreContext context, MemoryStream memoryStream)
    {
        _context = context;
        _memoryStream = memoryStream;
    }
    
    public async Task<object> UploadAsync(IFormFile formFile)
    {
        try
        {
            await formFile.CopyToAsync(_memoryStream);

            var file = new Models.File
            {
                Id = Guid.NewGuid(),
                FileData = _memoryStream.ToArray(),
                FileName = formFile.FileName,
                ContentType = formFile.ContentType,
                RegTime = DateTime.Now
            };
            
            await _context.Files.AddAsync(file);
            await _context.SaveChangesAsync();

            return "Sikeres mentés";
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<object> DownloadAsync(Guid id)
    {
        try
        {
            var file = await _context.Files.FindAsync(id);

            if (file == null) return "Nincs találat";
            return file;
        }
        catch (Exception e)
        {
            return e.Message;
        }
    }

    public async Task<object> GetAllAsync()
    {
        try
        {
            return await _context.Files.ToListAsync();
        }
        catch (Exception e)
        {
            return e.Message;
        }
    }

    public async Task<object> UpdateAsync(Guid id, IFormFile formFile)
    {
        try
        {
            var file = await _context.Files.FindAsync(id);
            if (file == null) return "Nincs találat";

            await formFile.CopyToAsync(_memoryStream);

            file.FileData = _memoryStream.ToArray();
            file.FileName = formFile.FileName;
            file.ContentType = formFile.ContentType;
            file.RegTime = DateTime.Now;

            await _context.SaveChangesAsync();

            return "Sikeres frissítés";
        }
        catch (Exception e)
        {
            return e.Message;
        }
    }

    public async Task<object> DeleteAsync(Guid id)
    {
        try
        {
            var file = await _context.Files.FindAsync(id);
            if (file == null) return "Nincs találat";

            _context.Files.Remove(file);
            await _context.SaveChangesAsync();

            return "Sikeres törlés";
        }
        catch (Exception e)
        {
            return e.Message;
        }
    }
}