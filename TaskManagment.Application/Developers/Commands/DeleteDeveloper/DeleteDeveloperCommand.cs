using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagment.Application.Developers.Commands.DeleteDeveloper
{
    public class DeleteDeveloperCommand : IRequest<Unit>
    {
        public int DeveloperId { get; set; }
    }
}
