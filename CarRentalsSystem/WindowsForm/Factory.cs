using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalsSystem.WindowsForm
{
    public class Factory
    {
        public static IModule CreateView(string moduleType)
        {
            if (moduleType == null) throw new ArgumentNullException(nameof(moduleType));

            // Follow if/else structure but use robust string comparison.
            // Accept the corrected name and keep the original variant to avoid breaking callers.
            if (string.Equals(moduleType, "Car Rental Dashboard", StringComparison.OrdinalIgnoreCase)
                || string.Equals(moduleType, "Car Rental DashBoard O", StringComparison.OrdinalIgnoreCase))
            {
                return new Dashboard();
            }
            else if (string.Equals(moduleType, "Customer", StringComparison.OrdinalIgnoreCase))
            {
                return new Customer();
            }
            else if (string.Equals(moduleType, "Vehicle", StringComparison.OrdinalIgnoreCase))
            {
                return new Vehicle();
            }
            else
            {
                throw new ArgumentException($"Unknown moduleType: '{moduleType}'", nameof(moduleType));
            }
        }
    }
}
