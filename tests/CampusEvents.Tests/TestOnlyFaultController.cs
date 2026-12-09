using Microsoft.AspNetCore.Mvc;

namespace CampusEvents.Tests;

// Esta ruta solo existe en el host de pruebas que registra este ensamblado.
public sealed class TestOnlyFaultController : Controller
{
	[Route("__test-only/fault")]
	public IActionResult Fail() => throw new InvalidOperationException("SyntheticFaultMarker");
}
