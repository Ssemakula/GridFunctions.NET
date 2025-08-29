using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GridRoutines
{
    public static partial class GridGetItem
    {
        /// <summary>
        /// Checks is <em>DataGridView</em> is empty
        /// </summary>
        /// <param name="dgv"></param>
        /// <returns></returns>
        public static bool IsEmptyGrid(this DataGridView dgv)  //Returns true if dgv is empty
        {
            return dgv.Rows.Count == 0;
        }

        /// <summary>
        /// Checks for last row in dgv
        /// </summary>
        /// <param name="dgv">The dgv <em>DataGridView</em></param>
        /// <returns><strong>true</strong> if last row</returns>
        public static bool IsLastRow(this DataGridView dgv)
        {
            if (IsEmptyGrid(dgv)) return true;
            int rowCount = dgv.RowCount;

            if (dgv.CurrentCell == null) return false;

            if (dgv.CurrentCell.RowIndex == rowCount - 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks for first row in dgv
        /// </summary>
        /// <param name="dgv">The dgv <em>DataGridView</em></param>
        /// <returns><strong>true</strong> if first row</returns>
        public static bool IsFirstRow(this DataGridView dgv)
        {
            if (IsEmptyGrid(dgv)) return true;

            if (dgv.CurrentCell == null) return false;

            if (dgv.CurrentCell.RowIndex == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Checks for middle rows in dgv
        /// </summary>
        /// <param name="dgv">The dgv <em>DataGridView</em></param>
        /// <returns><strong>true</strong> if one of the middle rows</returns>
        public static bool IsMiddleRows(this DataGridView dgv)
        {
            if (IsEmptyGrid(dgv)) return false;
            if (IsFirstRow(dgv) || IsLastRow(dgv)) return false;
            return true;
        }
    }
}