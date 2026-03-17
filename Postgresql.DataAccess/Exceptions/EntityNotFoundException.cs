using System;
using System.Collections.Generic;
using System.Text;

namespace Postgresql.DataAccess.Exceptions
{
    public class EntityNotFoundException : Exception
    {
        public EntityNotFoundException(string name) : base($"{name} entity not found.") { }
    }
}
