using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace RestauranteNFcode.Tests.Helpers;

internal static class ControllerTestHelper
{
    public static void SetupControllerSession(Controller controller, int? usuarioId = null, bool admin = false)
    {
        var httpContext = new DefaultHttpContext
        {
            Session = new TestSession()
        };

        if (usuarioId.HasValue)
        {
            httpContext.Session.SetInt32("UsuarioId", usuarioId.Value);
            httpContext.Session.SetString("IsAdmin", admin ? "1" : "0");
        }

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        controller.TempData = new TempDataDictionary(httpContext, new TestTempDataProvider());
    }
}
