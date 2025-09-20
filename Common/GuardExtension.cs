using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitcon.Common
{
    /// <summary>
    /// Gaurd extensions
    /// </summary>
    public static class GuardExtension
    {
        /// <summary>
        /// Checks for null and throws an <see cref="ArgumentNullException">exception</see>
        /// </summary>
        /// <param name="thisObject">Object to the tested</param>
        /// <param name="paramName">Name of the parameter of the object</param>
        public static void NotNull(this object thisObject, string paramName, string message = null)
        {
            if (thisObject == null)
            {
                if (string.IsNullOrWhiteSpace(message))
                    throw new ArgumentNullException(paramName);
                else
                    throw new ArgumentNullException(paramName, message);
            }
        }

        /// <summary>
        /// Checks for null or empty string and throws an <see cref="ArgumentNullException">exception</see>
        /// </summary>
        /// <param name="thisObject">String object to the tested</param>
        /// <param name="paramName">Name of the parameter of the object</param>
        public static void NotNullOrEmpty(this string thisObject, string paramName, string message = null)
        {
            if (string.IsNullOrEmpty(thisObject))
            {
                if (string.IsNullOrWhiteSpace(message))
                    throw new ArgumentNullException(paramName);
                else
                    throw new ArgumentNullException(paramName, message);
            }
        }

        /// <summary>
        /// Checks for null, empty or white space string and throws an <see cref="ArgumentNullException">exception</see>
        /// </summary>
        /// <param name="thisObject">String object to the tested</param>
        /// <param name="paramName">Name of the parameter of the object</param>
        public static void NotNullOrWhiteSpace(this string thisObject, string paramName, string message = null)
        {
            if (string.IsNullOrWhiteSpace(thisObject))
            {
                if (string.IsNullOrWhiteSpace(message))
                    throw new ArgumentNullException(paramName);
                else
                    throw new ArgumentNullException(paramName, message);
            }
        }

        /// <summary>
        /// Checks for null, empty enumerable and throws an <see cref="ArgumentNullException">exception</see>
        /// </summary>
        /// <param name="thisObject">IEnumerable object</param>
        /// <param name="paramName">Name of the parameter of the object</param>
        public static void NotEmpty<T>(this IEnumerable<T> thisObject, string paramName, string message = null)
        {
            if (thisObject == null || !thisObject.Any())
            {
                if (string.IsNullOrWhiteSpace(message))
                    throw new ArgumentNullException(paramName);
                else
                    throw new ArgumentNullException(paramName, message);
            }
        }

        /// <summary>
        /// Nots the null.
        /// </summary>
        /// <param name="thisGuid">The this unique identifier.</param>
        /// <param name="paramName">Name of the parameter.</param>
        /// <param name="message">The message.</param>
        public static void NotNull(this Guid thisGuid, string paramName, string message = null)
        {
            if(thisGuid == Guid.Empty)
            {
                if (string.IsNullOrWhiteSpace(message))
                    throw new ArgumentNullException(paramName);
                else
                    throw new ArgumentNullException(paramName, message);
            }
        }
    }
}
