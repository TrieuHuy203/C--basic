using System;
namespace bai22_1_OOP_Cshap
{
	public class HocSinh
	{
		// 15 auto implement properties
		public string Name { get; set; }
		public string Email { get; set;  }
		public string Phone { get; set; }

        public override string ToString()
        {
            return this.Name + " " + this.Phone + " " + this.Email;
        }

    }




}

