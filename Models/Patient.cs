using System.ComponentModel.DataAnnotations;

namespace hospital_application.Models
{
    public class Patient
    {
        public int Id { get; set; }
        [MaxLength(120)]
        public string? Name { get; set; }
        [MaxLength(120)]
        public string? Surname { get; set; }
        public string? DateBirth { get; set; }
        public string? SkinColor { get; set; }
        [MaxLength(120)]
        public string? Nacionality { get; set; }
        [MaxLength(120)]
        public string? Nationality { get; set; }
        [MaxLength(120)]
        public string? PlaceOfBirth { get; set; }
        [MaxLength(80)]
        public string? Gender { get; set; }
        [MaxLength(80)]
        public string? MaritalStatus { get; set; }
        [MaxLength(120)]
        public string? Profession { get; set; }
        [MaxLength(120)]
        public string? Scholarity { get; set; }
        public string? BirthCertificate { get; set; }
        public string? SisPrenatal { get; set; }
        public int? CNS { get; set; }
        public int? CPF { get; set; }
        public int? RG { get; set; }
        public int? RGUF { get; set; }
        public string? Issuer { get; set; }
        public string? DispatchDate { get; set; }
        public int? CEP { get; set; }
        [MaxLength(120)]
        public string? Address { get; set; }
        public string? HouseNumber { get; set; }
        public string? Complement { get; set; }
        [MaxLength(80)]
        public string? Neighborhood { get; set; }
        [MaxLength(80)]
        public string? City { get; set; }
        [MaxLength(80)]
        public string? State { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? TellFix { get; set; }
        public string? CellPhone { get; set; }
        [MaxLength(120)]
        public string? FathersName { get; set; }
        [MaxLength(120)]
        public string? MothersName { get; set; }
        [MaxLength(120)]
        public string? SpousesName { get; set; }
        [MaxLength(120)]
        public string? PersonResponsible { get; set; }
        public string? PSF { get; set; }
        public string? AgSaude { get; set; }
        public string? Obs { get; set; }
    }
}
