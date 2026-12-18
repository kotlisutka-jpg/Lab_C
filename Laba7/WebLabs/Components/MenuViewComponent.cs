using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebLabs.Models;

namespace WebLabs.Components
{
    public class MenuViewComponent : ViewComponent
    {
        private List<MenuItem> _menuItems = new List<MenuItem>
        {
            new MenuItem { Controller = "Home", Action = "Index", Text = "Lab 2" },
            new MenuItem { Controller = "Product", Action = "Index", Text = "Каталог" },
            new MenuItem { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" }
        };

        public IViewComponentResult Invoke()
        {
            var controller = ViewContext.RouteData.Values["controller"]?.ToString();
            var area = ViewContext.RouteData.Values["area"]?.ToString();

            foreach (var item in _menuItems)
            {
                bool matchController = !string.IsNullOrEmpty(controller) && controller.Equals(item.Controller);
                bool matchArea = !string.IsNullOrEmpty(area) && area.Equals(item.Area);

                if (matchController || matchArea)
                {
                    item.Active = "active";
                }
            }

            return View(_menuItems);
        }
    }
}
