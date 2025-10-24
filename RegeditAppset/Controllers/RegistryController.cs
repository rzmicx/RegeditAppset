using Microsoft.AspNetCore.Mvc;

public class RegistryController : Controller
{
    private readonly RegistryService _registryService;

    public RegistryController()
    {
        // Jika kamu menggunakan DI, ganti ini dengan injeksi IRegistryService
        _registryService = new RegistryService();
    }

    // GET: /Registry
    public IActionResult Index()
    {
        var values = _registryService.ReadMyApplicationKey();

        if (values == null)
        {
            ViewBag.Message = "Registry key HKEY_LOCAL_MACHINE\\SOFTWARE\\MyApplication tidak ditemukan atau tidak dapat diakses.";
            return View("Index", null);
        }

        return View(values);
    }
}
