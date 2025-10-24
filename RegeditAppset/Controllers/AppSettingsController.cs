using Microsoft.AspNetCore.Mvc;

public class AppSettingsController : Controller
{
    private readonly AppSettingsService _service;

    public AppSettingsController(AppSettingsService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View( _service.Settings);
    }

    [HttpGet]
    public IActionResult Edit()
    {
        ViewBag.Json = _service.GetJson();
        return View();
    }

    [HttpPost]
    public IActionResult Edit(string json)
    {
        if (_service.TryUpdateSettings(json, out string error))
        {
            ViewBag.Message = "Settings berhasil diperbarui!";
        }
        else
        {
            ViewBag.Message = error;
        }

        ViewBag.Json = _service.GetJson();
        return View();
    }
}
