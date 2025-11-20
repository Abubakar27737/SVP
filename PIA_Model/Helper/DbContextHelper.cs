using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using PIA_Model.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace PIA_Model.Helper
{
    public static class DbContextHelper
    {
        public static void IsActiveAutomaticBuilder(ModelBuilder builder)
        {
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                //other automated configurations left out
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    entityType.AddIsActiveQueryFilter();
                }
            }
        }

        public static void AddIsActiveQueryFilter(this IMutableEntityType entityData)
        {
            var methodToCall = typeof(DbContextHelper).GetMethod(nameof(GetIsActiveFilter),
                    BindingFlags.NonPublic | BindingFlags.Static).MakeGenericMethod(entityData.ClrType);

            var filter = methodToCall.Invoke(null, new object[] { });
            entityData.QueryFilter = (LambdaExpression)filter;
            entityData.AddIndex(entityData.FindProperty(nameof(BaseEntity.IsActive)));
        }

        private static LambdaExpression GetIsActiveFilter<TEntity>()
            where TEntity : BaseEntity
        {
            Expression<Func<TEntity, bool>> filter = x => x.IsActive;
            return filter;
        }
    }
}
