/*
 * DAWN OF LIGHT - The first free open source DAoC server emulator
 *
 * This program is free software; you can redistribute it and/or
 * modify it under the terms of the GNU General Public License
 * as published by the Free Software Foundation; either version 2
 * of the License, or (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program; if not, write to the Free Software
 * Foundation, Inc., 59 Temple Place - Suite 330, Boston, MA  02111-1307, USA.
 *
 */

using DOL.Database.Attributes;

namespace DOL.Database
{
    [DataTable(TableName = "LanguageSpell")]
    public class DBLanguageSpell : LanguageDataObject
    {
        #region Variables
        private string m_name = "";
        private string m_description = "";
        private string m_target = "";
        private string m_message1 = "";
        private string m_message2 = "";
        private string m_message3 = "";
        private string m_message4 = "";
        #endregion Variables

        public DBLanguageSpell()
            : base() { }

        #region Properties
        public override eTranslationIdentifier TranslationIdentifier
        {
            get { return eTranslationIdentifier.eSystem; }
        }

        /// <summary>
        /// Gets or sets the translated name.
        /// </summary>
        [DataElement(AllowDbNull = true)]
        public string Name
        {
            get { return m_name; }
            set
            {
                Dirty = true;
                m_name = value;
            }
        }

        /// <summary>
        /// Gets or sets the translated desciption.
        /// </summary>
        [DataElement(AllowDbNull = true)]
        public string Description
        {
            get { return m_description; }
            set
            {
                Dirty = true;
                m_description = value;
            }
        }

        /// <summary>
        /// Gets or sets the translated target of the spell.
        /// </summary>
        [DataElement(AllowDbNull = true)]
        public string Target
        {
            get { return m_target; }
            set
            {
                Dirty = true;
                m_target = value;
            }
        }

        /// <summary>
        /// Gets or sets message 1.
        /// </summary>
        [DataElement(AllowDbNull = true)]
        public string Message1
        {
            get { return m_message1; }
            set
            {
                Dirty = true;
                m_message1 = value;
            }
        }

        /// <summary>
        /// Gets or sets message 2.
        /// </summary>
        [DataElement(AllowDbNull = true)]
        public string Message2
        {
            get { return m_message2; }
            set
            {
                Dirty = true;
                m_message2 = value;
            }
        }
        
        /// <summary>
        /// Gets or sets message 3.
        /// </summary>
        [DataElement(AllowDbNull = true)]
        public string Message3
        {
            get { return m_message3; }
            set
            {
                Dirty = true;
                m_message3 = value;
            }
        }
        
        /// <summary>
        /// Gets or sets message 4.
        /// </summary>
        [DataElement(AllowDbNull = true)]
        public string Message4
        {
            get { return m_message4; }
            set
            {
                Dirty = true;
                m_message4 = value;
            }
        }
        #endregion Properties
    }
}