using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using webTaiGame.Models;
using System.Linq;

namespace webTaiGame.Data
{
    public class MemberData
    {
        private static string _filepath = "danhsachthanhvien.json";
        private static List<Member> _member = new List<Member>();
        public static List<Member> GetMembers()
        {
            if (_member.Count == 0)
            {
                if (File.Exists(_filepath))
                {
                    string jsonContent = File.ReadAllText(_filepath);
                    _member = JsonSerializer.Deserialize<List<Member>>(jsonContent) ?? new List<Member>();
                }

                if (_member.Count == 0)
                {
                    TaoDuLieuMau();
                    LuuVaoFile();
                }
            }
            return _member;
        }
        public static Member? GetMemberById(int? mssv)
        {
            if (mssv == null) return null;

            return GetMembers().FirstOrDefault(m => m.MSSV == mssv);
        }
        public static void AddMember(Member newMember)
        {
            GetMembers();
            _member.Add(newMember);
            LuuVaoFile();
        }
        public static void UpdateMember(Member UpdatedMember)
        {
            GetMembers();
            var oldMem = _member.FirstOrDefault(m => m.MSSV == UpdatedMember.MSSV);
            if (oldMem != null)
            {
                oldMem.Mem_name = UpdatedMember.Mem_name;
                oldMem.Mem_role = UpdatedMember.Mem_role;
                oldMem.Mem_avatar = UpdatedMember.Mem_avatar;

                LuuVaoFile();
            }
        }
        public static void DeleteMember(int id)
        {
            GetMembers();
            var mem = _member.FirstOrDefault(m => m.MSSV == id);
            if (mem != null)
            {
                _member.Remove(mem);
                LuuVaoFile();
            }
        }
        public static void LuuVaoFile()
        {
            string jsonContent = JsonSerializer.Serialize(
                _member, new JsonSerializerOptions { WriteIndented = true});

            File.WriteAllText( _filepath, jsonContent );
        }

        public static void TaoDuLieuMau()
        {
            _member.Add(new Member()
            {
                MSSV = 2312001,
                Mem_name = "Nguyen Van A",
                Mem_role = "Team Leader / Fullstack Dev",
                Mem_avatar = "https://placehold.co/300x300/000000/FFF?text=LEADER"
            });
        }
    }
}
