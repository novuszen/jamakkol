using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jamakkol.RequestBuilder
{
    public interface IPlanetaryPositions
    {
        Task<Birthdetails> GetBirthdetails(Birthdetails birthdetails);

    }
    public class PlanetaryPositions : IPlanetaryPositions
    {
        public async Task<Birthdetails> GetBirthdetails(Birthdetails birthdetails)
        {
            var birthDetails = new Birthdetails()
            {
                birthPlace = new Birthplace()
                {
                    // country = 
                }
            };
            return birthDetails;
        }
    }
}
