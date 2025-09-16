using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home_Work_2_DB.Models
{
    public record class Student(string Name, int Age);

    public record class Product(string Name, decimal Price);

    public record class Students_1(string Name, string Faculty);

}
