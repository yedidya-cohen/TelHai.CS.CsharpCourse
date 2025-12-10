using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telhai.CS.CsharpCourse._05_Wpflinq.Models;

namespace Telhai.CS.CsharpCourse._05_Wpflinq.Interfaces
{
    public interface ISongService
    {
        List<Song> GenerateSongs(int count);
    }
}
