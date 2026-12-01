using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Videos
{
    public interface IVideoGenerator
    {
        string Generate(string title);
    }
}
