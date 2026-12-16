using System;
using System.Collections.Generic;
using System.Text;


namespace Shared
{
    /// <summary>
    /// у сима обязан быть Id
    /// </summary>
    public interface IDomainObject
    {
        int Id { get; set; }
    }
}