using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace SchoolManagement.Models
{
    public class SchoolData_modal
    {
        public int Id { get; set; }
        public int Sr_No { get; set; }
        public string SchoolName { get; set; }
        public string SchoolAddress { get; set; }
        public string FacualityName { get; set; }
        public string FacualityAddress { get;set; }
    }
    public class ResponseModel<T>
    {
        public T Data { get; set; }
        public bool status { get; set; }
        public string message { get; set; }
    }
}