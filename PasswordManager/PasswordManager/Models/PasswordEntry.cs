using System;

namespace PasswordManager.Models
{
    public class PasswordEntry
    {
        public Guid Id { get; set; }
        public DateTime Created {  get; set; }
        public string Account {  get; set; }
        public string Link {  get; set; }
        public string Username {  get; set; }
        public string EncryptedPassword {  get; set; }
        public string Notes { get; set; }
    }
}
