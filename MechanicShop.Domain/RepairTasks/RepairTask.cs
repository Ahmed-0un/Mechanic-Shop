using MechanicShop.Domain.Abstraction;
using MechanicShop.Domain.Parts;
using MechanicShop.Domain.Common.Results;


namespace MechanicShop.Domain.RepairTasks
{
    public sealed class RepairTask : AuditTableEntity
    {
        public string Name { get; private set; }
        public decimal LaborCost { get; private set; }
        public RepairDurationInMinutes EstimatedDurationInMins { get; private set; }

        private readonly List<Part> _parts = [];
        public IEnumerable<Part> Parts => _parts.AsReadOnly();


        public decimal TotalCost => LaborCost + Parts.Sum(p => p.Cost * p.Quantity);


#pragma warning disable CS8618
        private RepairTask() { }


        private RepairTask(
            Guid Id,
            string Name,
            decimal LaborCost,
            RepairDurationInMinutes EstimatedDurationInMins,
            List<Part> parts
            ) : base(Id)
        {
            this.Name = Name;
            this.LaborCost = LaborCost;
            this.EstimatedDurationInMins = EstimatedDurationInMins;
            this._parts = parts;
        }


        public static Result<RepairTask> Create(Guid Id,
            string Name,
            decimal LaborCost,
            RepairDurationInMinutes EstimatedDurationInMins,
            List<Part> parts
            )
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                return RepairTaskErrors.NameRequired;
            }

            if (LaborCost <= 0)
            {
                return RepairTaskErrors.LaborCostInvalid;
            }

            if (!Enum.IsDefined(EstimatedDurationInMins))
            {
                return RepairTaskErrors.DurationInvalid;
            }

            if (parts.Count <= 0)
            {
                return RepairTaskErrors.AtLeastOneRepairTaskIsRequired;
            }

            return new RepairTask(Id, Name, LaborCost, EstimatedDurationInMins, parts);
        }


        public Result<Updated> Update (
            string name,
            decimal laborCost,
            RepairDurationInMinutes estimatedDurationInMins)
        {

            if (string.IsNullOrWhiteSpace(name))
            {
                return RepairTaskErrors.NameRequired;
            }

            if (laborCost <= 0)
            {
                return RepairTaskErrors.LaborCostInvalid;
            }

            if (!Enum.IsDefined(estimatedDurationInMins))
            {
                return RepairTaskErrors.DurationInvalid;
            }

            Name = name;
            LaborCost = laborCost;
            EstimatedDurationInMins = estimatedDurationInMins;

            return Result.Updated;
        }


        public Result<Updated> UpsertParts(List<Part> incomingParts)
        {
            _parts.RemoveAll(existing => incomingParts.All(p => p.Id != existing.Id));

            foreach (var incoming in incomingParts)
            {
                var existing = _parts.FirstOrDefault(p => p.Id == incoming.Id);
                if (existing is null)
                {
                    _parts.Add(incoming);
                }
                else
                {
                    var updatePartResult = existing.Update(incoming.Name, incoming.Cost, incoming.Quantity);
                    if (updatePartResult.IsError)
                    {
                        return updatePartResult.Errors;
                    }
                }
            }

            return Result.Updated;
        }


    }
}
