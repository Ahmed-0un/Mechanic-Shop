using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MechanicShop.Domain
{

    //معناه إن الكلاس ده غير مكتمل ككيان مستقل abstract
    public abstract class Entity
    {
        //عشان الكلاسات اللي بتورث منه بس هي اللي تقدر تناديه protected
        protected Entity() { }


        private readonly List<DomainEvent> _domainEvents = [];

        public Guid Id { get ; }

        protected Entity(Guid id) {

            Id = id == Guid.Empty ? Guid.NewGuid() : id;
        }


        public void AddDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }


        public void RemoveDomainEvent(DomainEvent domainEvent)
        {
            _domainEvents.Remove(domainEvent);
        }

        public void ClearDomainEvent()
        {
            _domainEvents.Clear();
        }

    }
}
