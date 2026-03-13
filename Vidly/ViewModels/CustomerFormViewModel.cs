using System.Collections.Generic;
using Vidly.Models;

namespace Vidly.ViewModels
{
    public class CustomerFormViewModel
    {
        public IEnumerable<MembershipType> MembershipTypes { get; set; }  //--when you just need iterate through the list
        //public List<MembershipType> MembershipTypes { get; set; }       //-- when you need operate with the list objects
        public Customer Customer { get; set; }  
    }
}