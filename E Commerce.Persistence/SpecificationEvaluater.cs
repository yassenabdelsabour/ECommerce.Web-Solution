using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence
{
    internal static class SpecificationEvaluater
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, Tkey>(IQueryable<TEntity> EntryPoint, 
            ISpecifications<TEntity,Tkey> specifications)  where TEntity : BaseEntity<Tkey>
        {
            var Query = EntryPoint;

            if (specifications is not null)
            {
                if (specifications.Critria is not null)
                {
                    Query = Query.Where(specifications.Critria);
                }

                if (specifications.IncludeExpressions is not null&& specifications.IncludeExpressions.Any())
                {
                   Query= specifications.IncludeExpressions
                        .Aggregate(Query, (CurrentQuery, IncludeExp) => CurrentQuery.Include(IncludeExp));
                }
                if (specifications.OrderBy is not null)
                {
                    Query = Query.OrderBy(specifications.OrderBy);
                }
                if (specifications.OrderByDescending is not null)
                {
                    Query = Query.OrderByDescending(specifications.OrderByDescending);
                }
                if(specifications.IsPaginated)
                {
                    Query = Query.Skip(specifications.Skip).Take(specifications.Take);
                }
            }
            
            return Query;
        }

    }
}
