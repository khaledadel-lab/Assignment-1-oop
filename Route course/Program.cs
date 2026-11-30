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

            #region Question2
            //a) Identify at least three problems with this design from an encapsulation perspective.
            /*All fields are public so anyone can change their values.
              There is no validation to check if the values are correct.
              The data is not protected from wrong values.
              Anyone can change the fields directly without any control.*/

            //b) How can private fields and public properties improve this design?
            /*Private fields protect the data from direct access.
              Public properties allow us to read and change the data in a better way We can also use validation to make sure that the values are correct before saving them.*/
            #endregion
        }
    }
}
     
