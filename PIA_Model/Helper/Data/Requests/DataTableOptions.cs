using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace PIA_Model.Helper.Data.Requests
{
    [ModelBinder(BinderType = typeof(CustomDataTableEntityBinder))]
    public class DataTableOptions
    {
        public string dateRangeColumnName { get; set; }
        public string dateFromField { get; set; }
        public string dateToField { get; set; }
        //[JsonProperty("draw")]
        public string Draw { get; set; }
        //[JsonProperty("start")]
        public int Start { get; set; }
        //[JsonProperty("length")]
        public int Length { get; set; }
        //[JsonProperty("order")]
        public List<DataTableColumnOrder> order { get; set; }
        //[JsonProperty("columns")]
        public List<DataTableColumn> columns { get; set; }
        //[JsonProperty("search")]
        public DataTableColumnSearch search { get; set; }
        //[JsonProperty("params")]
        public List<string> Params { get; set; }

        public DataTableOptions() { }

        //public DataTableOptions(SerializationInfo info, StreamingContext context)
        //{
        //    search = new DataTableColumnSearch();
        //    Params = new List<string>();

        //    Draw = info.GetString("draw");
        //    Start = info.GetInt32("start");
        //    Length = info.GetInt32("length");
        //    order = (List<DataTableColumnOrder>)info.GetValue("order", typeof(List<DataTableColumnOrder>));
        //    columns = (List<DataTableColumn>)info.GetValue("columns", typeof(List<DataTableColumn>));
        //    search = (DataTableColumnSearch)info.GetValue("search", typeof(DataTableColumnSearch));
        //    Params = (List<string>)info.GetValue("params", typeof(List<string>));

        //}

    }

    public class DataTableColumn
    {
        //[JsonProperty("data")]
        public string data { get; set; }
        //[JsonProperty("name")]
        public string name { get; set; }
        //[JsonProperty("searchable")]
        public bool searchable { get; set; }
        //[JsonProperty("orderable")]
        public bool orderable { get; set; }
        //[JsonProperty("search")]
        public DataTableColumnSearch search { get; set; }

        public DataTableColumn() { }

        //protected DataTableColumn(SerializationInfo info, StreamingContext context)
        //{
        //    Data = info.GetString("data");
        //    Name = info.GetString("name");
        //    Searchable = info.GetBoolean("searchable");
        //    Orderable = info.GetBoolean("orderable");
        //    Search = (DataTableColumnSearch)info.GetValue("search", typeof(DataTableColumnSearch));
        //}
    }
    public class DataTableColumnSearch
    {
        //[JsonProperty("value")]
        public string value { get; set; }
        //[JsonProperty("regex")]
        public bool regex { get; set; }

        public DataTableColumnSearch() { }

        //protected DataTableColumnSearch(SerializationInfo info, StreamingContext context)
        //{
        //    Value = info.GetString("value");
        //    Regex = info.GetBoolean("regex");
        //}
    }
    public class DataTableColumnOrder
    {
        //[JsonProperty("column")]
        public int Column { get; set; }
        //[JsonProperty("dir")]
        public string Dir { get; set; }

        public DataTableColumnOrder() { }

        //protected DataTableColumnOrder(SerializationInfo info, StreamingContext context)
        //{
        //    Column = info.GetInt16("column");
        //    Dir = info.GetString("dir");
        //}
    }
}
