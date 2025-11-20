using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PIA_Model.Helper.Data.Requests;

namespace PIA_Model.Helper.Data
{
    public class CustomDataTableEntityBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            //var modelName = bindingContext.ModelName;

            // Try to fetch the value of the argument by name
            //var valueProviderResult =
            //    bindingContext.ValueProvider.GetValue("draw");
            var allValues = bindingContext.HttpContext.Request.Query;
            DataTableOptions DTOs = new DataTableOptions
            {
                Draw = allValues.FirstOrDefault(a => a.Key == "draw").Value,
                Start = Convert.ToInt32(allValues.FirstOrDefault(a => a.Key == "start").Value),
                Length = Convert.ToInt32(allValues.FirstOrDefault(a => a.Key == "length").Value),
                dateRangeColumnName = allValues.FirstOrDefault(a => a.Key == "dateRangeColumnName").Value,
                dateFromField = allValues.FirstOrDefault(a => a.Key == "dateFromField").Value,
                dateToField = allValues.FirstOrDefault(a => a.Key == "dateToField").Value
            };

            //if (allValues.ContainsKey("params"))
            //{
            //    DTOs.Params = allValues.Where(a => a.Key.Contains("params")).Select(a => a.Value).ToList();                
            //}
            if (allValues.Any(a => a.Key.Length > 9 && a.Key.Substring(0, 9).Contains("columns")))
            {
                var myListIndex = 0;
                var myListIndexComparer = 0;
                var allColumns = allValues.Where(a => a.Key.Length > 9 && a.Key.Substring(0, 9).Contains("columns")).ToList();
                DataTableColumn DTC = new DataTableColumn();
                DataTableColumnSearch DTCS = new DataTableColumnSearch();
                DTOs.columns = new List<DataTableColumn>();
                foreach (var column in allColumns)
                {
                    var perColumnArray = column.Key.Split(new char[] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
                    var rawIndex = perColumnArray[1];

                    if (!int.TryParse(rawIndex, out myListIndex))
                    {
                        return Task.CompletedTask;
                    }

                    if (myListIndexComparer != myListIndex)
                    {
                        DTC.search = DTCS;
                        DTOs.columns.Add(DTC);
                        DTC = new DataTableColumn();
                        DTCS = new DataTableColumnSearch();
                    }
                    myListIndexComparer = myListIndex;
                    switch (perColumnArray[2])
                    {
                        case "data":
                            DTC.data = column.Value;
                            break;
                        case "name":
                            DTC.name = column.Value;
                            break;
                        case "searchable":
                            DTC.searchable = String.IsNullOrWhiteSpace(column.Value) ? false : Convert.ToBoolean(column.Value);
                            break;
                        case "orderable":
                            DTC.orderable = String.IsNullOrWhiteSpace(column.Value) ? false : Convert.ToBoolean(column.Value);
                            break;
                        case "search":
                            if (perColumnArray[3] == "regex")
                            {
                                DTCS.regex = String.IsNullOrWhiteSpace(column.Value) ? false : Convert.ToBoolean(column.Value);
                            }
                            if (perColumnArray[3] == "value")
                            {
                                DTCS.value = column.Value;
                            }
                            break;
                    }

                    if (allColumns.IndexOf(column) == allColumns.IndexOf(allColumns.Last()))
                    {
                        DTC.search = DTCS;
                        DTOs.columns.Add(DTC);
                    }
                }
            }
            if (allValues.Any(a => a.Key.Length > 7 && a.Key.Substring(0, 7).Contains("order")))
            {
                var myListIndex = 0;
                var myListIndexComparer = 0;
                var allOrders = allValues.Where(a => a.Key.Length > 7 && a.Key.Substring(0, 7).Contains("order")).ToList();
                DataTableColumnOrder DTCO = new DataTableColumnOrder();
                DTOs.order = new List<DataTableColumnOrder>();
                foreach (var order in allOrders)
                {
                    var perColumnArray = order.Key.Split(new char[] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries);
                    var rawIndex = perColumnArray[1];

                    if (!int.TryParse(rawIndex, out myListIndex))
                    {
                        return Task.CompletedTask;
                    }

                    if (myListIndexComparer != myListIndex)
                    {
                        DTOs.order.Add(DTCO);
                        DTCO = new DataTableColumnOrder();
                    }
                    myListIndexComparer = myListIndex;
                    switch (perColumnArray[2])
                    {
                        case "column":
                            DTCO.Column = Convert.ToInt32(order.Value);
                            break;
                        case "dir":
                            DTCO.Dir = order.Value;
                            break;
                    }
                    if (allOrders.IndexOf(order) == allOrders.IndexOf(allOrders.Last()))
                    {
                        DTOs.order.Add(DTCO);
                    }
                }
            }
            if (allValues.Any(a => a.Key.Length > 7 && a.Key.Substring(0, 8).Contains("search")))
            {
                var allSearches = allValues.Where(a => a.Key.Length > 8 && a.Key.Substring(0, 8).Contains("search")).ToList();
                DataTableColumnSearch DTCS = new DataTableColumnSearch();
                DTOs.search = new DataTableColumnSearch();
                foreach (var search in allSearches)
                {
                    var perColumnArray = search.Key.Split(new char[] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries);

                    switch (perColumnArray[1])
                    {
                        case "value":
                            DTCS.value = search.Value;
                            break;
                        case "regex":
                            DTCS.regex = String.IsNullOrWhiteSpace(search.Value) ? false : Convert.ToBoolean(search.Value);
                            break;
                    }
                    if (allSearches.IndexOf(search) == allSearches.IndexOf(allSearches.Last()))
                    {
                        DTOs.search = DTCS;
                    }
                }
            }

            //if (valueProviderResult == ValueProviderResult.None)
            //{
            //    return Task.CompletedTask;
            //}

            //bindingContext.ModelState.SetModelValue(modelName,
            //    valueProviderResult);

            //var value = valueProviderResult.FirstValue;

            // Check if the argument value is null or empty
            //if (string.IsNullOrEmpty(value))
            //{
            //    return Task.CompletedTask;
            //}

            //int id = 0;
            //if (!int.TryParse(value, out id))
            //{
            //    // Non-integer arguments result in model state errors
            //    bindingContext.ModelState.TryAddModelError(
            //                            modelName,
            //                            "Author Id must be an integer.");
            //    return Task.CompletedTask;
            //}

            // Model will be null if not found, including for 
            // out of range id values (0, -3, etc.)
            //var model = _db.Authors.Find(id);
            bindingContext.Result = ModelBindingResult.Success(DTOs);
            return Task.CompletedTask;
        }
    }
}
