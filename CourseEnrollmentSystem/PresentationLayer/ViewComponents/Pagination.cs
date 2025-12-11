using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;
namespace PresentationLayer.ViewComponents;
public class Pagination : ViewComponent
{
  private PaginationViewComponentModel paginationView = new PaginationViewComponentModel();

  public IViewComponentResult Invoke(
    int pageSize,
    int listLength,
    string actionName,
    string controllerName)
  {
     paginationView.ActionName = actionName;
     paginationView.ControllerName = controllerName;
     paginationView.TotalPages = listLength % pageSize != 0 ? listLength / pageSize + 1 : listLength / pageSize;
    return View(paginationView);
  }

  public void loadData(
    int pageNumber,
    int pageSize,
    List<object> data,
    out List<object> paginatedData)
  {
    paginatedData = new List<object>();
    int length = pageSize * pageNumber;
    int index = length - pageSize;
    int count = 0;
    for (int i = index; i < length; i++)
    {
      if (data[i] != null)
      {
        paginatedData[count] = data[i];
        count++;
      }
    }
    Console.WriteLine(paginatedData);
  }
}