/*
 * 2026-12-28
 */
using Microsoft.EntityFrameworkCore;

namespace Dao {

    public static class SqlServerDateTime {

        /// <summary>
        /// SQL Serverの現在日時を取得する
        /// </summary>
        /// <returns>SQL Serverの現在日時</returns>
        public static async Task<DateTime> GetNowAsync() {

            using AppDbContext db = new();

            return await db.Database
                           .SqlQuery<DateTime>($"SELECT GETDATE() AS Value")
                           .SingleAsync();
        }

        /// <summary>
        /// SQL Serverの現在日時を取得する
        /// 既存のDbContextを使用する
        /// </summary>
        /// <param name="db">共有DbContext</param>
        /// <returns>SQL Serverの現在日時</returns>
        public static async Task<DateTime> GetNowAsync(AppDbContext db) {

            return await db.Database
                           .SqlQuery<DateTime>($"SELECT GETDATE() AS Value")
                           .SingleAsync();
        }
    }
}