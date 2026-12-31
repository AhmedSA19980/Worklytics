using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.DTOs.users
{
    public class UsersBelongToDepartmentDTO
    {

       public int  Id {  get; set; }
        
        public string HireDate { get; set; }
        public string DepName { get; set; }
        public string Email { get; set; }
        public string EmpNo { get; set; }

        public int? ManagerId { get; set; }
       
        public string Username { get; set; }

        public List<string>  Roles {  get; set; }
    
        public int PositionId { get; set; }
        public string PosName { get; set; }
    }
}
