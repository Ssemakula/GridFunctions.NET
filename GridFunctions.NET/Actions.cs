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
        /// Clears current selection
        /// </summary>
        /// <param name="dgv"></param>
        public static void ClearGridSelection(this DataGridView dgv) //Clear selection
        {
            DataGridViewSelectionMode oldMode = dgv.SelectionMode;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ClearSelection();
            dgv.SelectionMode = oldMode;
        }

        //-----------------Edit on/off-----------------------------------------------------------------//
        // Return true is at least one column was modified, false otherwise

        /// <summary>
        /// Turn on edit for a list of columns using column names
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="writeColumns"></param>
        /// <returns>Return true if at least one column was modified, false otherwise</returns>
        public static bool EnableEditColumns(this DataGridView dgv, List<string> writeColumns)
        {
            bool result = false;
            foreach (string columnName in writeColumns)
            {
                //Processing here
                DataGridViewColumn? column = dgv.Columns[columnName];
                if (column != null)
                {
                    column.ReadOnly = false;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Turn on edit for a list of columns using column index
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="writeColumns"></param>
        /// <returns>Return true if at least one column was modified, false otherwise</returns>
        public static bool EnableEditColumns(this DataGridView dgv, List<int> writeColumns)
        {
            bool result = false;
            foreach (int columnIndex in writeColumns)
            {
                //Processing here
                if (columnIndex >= 0 && columnIndex < dgv.Columns.Count)
                {
                    DataGridViewColumn column = dgv.Columns[columnIndex];
                    column.ReadOnly = false;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Turn on edit for a column using column name
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="writeColumn"></param>
        /// <returns>Return true if column was modified, false otherwise</returns>
        public static bool EnableEditColumns(this DataGridView dgv, string writeColumn)
        {
            bool result = false;
            //Processing here
            DataGridViewColumn? column = dgv.Columns[writeColumn];
            if (column != null)
            {
                column.ReadOnly = false;
                result = true;
            }
            return result;
        }

        /// <summary>
        /// Turn on edit for a column using column index
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="writeColumn"></param>
        /// <returns>Return true if column was modified, false otherwise</returns>
        public static bool EnableEditColumns(this DataGridView dgv, int writeColumn)
        {
            bool result = false;
            //Processing here
            if (writeColumn >= 0 && writeColumn < dgv.Columns.Count)
            {
                DataGridViewColumn column = dgv.Columns[writeColumn];
                column.ReadOnly = false;
                result = true;
            }
            return result;
        }

        /// <summary>
        /// Turn off edit for a list of columns using column names
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="readOnlyColumns"></param>
        /// <returns>Return true if at least one column was modified, false otherwise</returns>
        public static bool DisableEditColumns(this DataGridView dgv, List<string> readOnlyColumns)
        {
            bool result = false;
            foreach (string columnName in readOnlyColumns)
            {
                //Processing here
                DataGridViewColumn? column = dgv.Columns[columnName];
                if (column != null)
                {
                    column.ReadOnly = true;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Turn off edit for a list of columns using column index
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="readOnlyColumns"></param>
        /// <returns>Return true if at least one column was modified, false otherwise</returns>
        public static bool DisableEditColumns(this DataGridView dgv, List<int> readOnlyColumns)
        {
            bool result = false;
            foreach (int columnIndex in readOnlyColumns)
            {
                //Processing here
                if (columnIndex >= 0 && columnIndex < dgv.Columns.Count)
                {
                    DataGridViewColumn column = dgv.Columns[columnIndex];
                    column.ReadOnly = true;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Turn off edit for a column using column name
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="readOnlyColumn"></param>
        /// <returns>Return true if column was modified, false otherwise</returns>
        public static bool DisableEditColumns(this DataGridView dgv, string readOnlyColumn)
        {
            bool result = false;
            //Processing here
            DataGridViewColumn? column = dgv.Columns[readOnlyColumn];
            if (column != null)
            {
                column.ReadOnly = true;
                result = true;
            }
            return result;
        }

        /// <summary>
        /// Turn off edit for a column using column index
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="readOnlyColumn"></param>
        /// <returns>Return true if column was modified, false otherwise</returns>
        public static bool DisableEditColumns(this DataGridView dgv, int readOnlyColumn)
        {
            bool result = false;
            //Processing here
            if (readOnlyColumn >= 0 && readOnlyColumn < dgv.Columns.Count)
            {
                DataGridViewColumn column = dgv.Columns[readOnlyColumn];
                column.ReadOnly = true;
                result = true;
            }
            return result;
        }
    }
}