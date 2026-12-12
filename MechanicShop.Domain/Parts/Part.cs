using MechanicShop.Domain.Abstraction;
using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MechanicShop.Domain.Parts
{
    public sealed class Part :AuditTableEntity
    {
        public string? Name { get; private set; }
        public decimal Cost { get; private set; }
        public int Quantity { get; private set; }


        private Part() { }


        private Part(Guid Id, string? Name, decimal Cost, int Quantity) : base(Id)
        {
            this.Name= Name;
            this.Cost= Cost;
            this.Quantity=Quantity;
        }

        public static Result<Part> Create(Guid id, string name, decimal cost, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return PartErrors.NameRequired;
            }

            if (cost <= 0 || cost > 10000)
            {
                return PartErrors.CostInvalid;
            }

            if (quantity <= 0 || quantity > 10)
            {
                return PartErrors.QuantityInvalid;
            }

            return new Part(id, name.Trim(), cost, quantity);
        }


        public Result<Updated> Update(string? name, decimal cost, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return PartErrors.NameRequired;
            }

            if (cost <= 0 || cost > 10000)
            {
                return PartErrors.CostInvalid;
            }

            if (quantity <= 0 || quantity > 10)
            {
                return PartErrors.QuantityInvalid;
            }


            Name = name.Trim();
            Cost = cost;
            Quantity = quantity;

            return Result.Updated;
        }

    }
}
