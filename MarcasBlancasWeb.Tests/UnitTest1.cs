using Microsoft.AspNetCore.Mvc;
using MarcasBlancasWeb.Controllers;
using MarcasBlancasWeb.Models;

namespace MarcasBlancasWeb.Tests;

public class UnitTest1
{
    [Fact]
    public void Index_ReturnsViewResult_WithProductViewModel()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        var result = controller.Index();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.NotNull(viewResult.Model);
        var model = Assert.IsType<ProductViewModel>(viewResult.Model);
        Assert.Empty(model.Products);
    }
}
