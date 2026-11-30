using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace Route_course
{
    internal class Program
    {

        static void Main(string[] args)
        {
            #region Question1
            //a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
            //DeliveryAddress is a struct so it is a value type When we copy it we get a new copy with the same values If we change the copy the original variable will not change.
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
            //Customer is a class so it is a reference type Both variables refer to the same object If we change the object using one variable the changes will also appear in the other variable.
            #endregion
        }
    }
}
     
