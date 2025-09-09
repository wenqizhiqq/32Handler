using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EW.Hanlder.Common.Commons
{
    public static class PaginationHelper
    {
        /// <summary>
        /// 通用分页查询
        /// </summary>
        public static PagedResult<T> ToPagedResult<T>(this IQueryable<T> query,
            int pageNumber, int pageSize, int totalCount,
            string sortField = null, bool sortDesc = false,
            params Expression<Func<T, bool>>[] conditions)
        {
            // 应用查询条件
            if (conditions != null)
            {
                foreach (var condition in conditions)
                {
                    if (condition != null)
                    {
                        query = query.Where(condition);
                    }
                }
            }

            // 应用排序
            if (!string.IsNullOrEmpty(sortField))
            {
                query = sortDesc ?
                    query.OrderByDescending(sortField) :
                    query.OrderBy(sortField);
            }

            var result = new PagedResult<T>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = query.Count(),
                Items = query.Skip((pageNumber - 1) * pageSize)
                           .Take(pageSize)
                           .ToList()
            };

            return result;
        }

        /// <summary>
        /// 动态排序扩展方法
        /// </summary>
        public static IOrderedQueryable<T> OrderBy<T>(this IQueryable<T> source, string propertyName)
        {
            return source.OrderBy(ToLambda<T>(propertyName));
        }

        public static IOrderedQueryable<T> OrderByDescending<T>(this IQueryable<T> source, string propertyName)
        {
            return source.OrderByDescending(ToLambda<T>(propertyName));
        }

        private static Expression<Func<T, object>> ToLambda<T>(string propertyName)
        {
            var parameter = Expression.Parameter(typeof(T));
            var property = Expression.Property(parameter, propertyName);
            var propAsObject = Expression.Convert(property, typeof(object));
            return Expression.Lambda<Func<T, object>>(propAsObject, parameter);
        }

    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
