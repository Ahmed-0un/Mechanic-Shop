namespace MechanicShop.Domain.Abstraction
{
    public abstract class AuditTableEntity :Entity
    {

        protected AuditTableEntity() { }

        protected AuditTableEntity(Guid id):base(id) { }

        public DateTimeOffset CreatedAtUTC { get; set; }

        public string? CreatedBy { get; set; }

        public DateTimeOffset LastModifiedUTC { get; set; }

        public string? LastModifiedBy { get; set; }


    }
}
