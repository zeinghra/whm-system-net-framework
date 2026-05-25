using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class SectionService
    {
        private readonly SectionRepository _sectionsRepo;

        public SectionService() { _sectionsRepo = new SectionRepository(); }

        // Get all sections
        public List<Section> GetAllSections()
        {
            return _sectionsRepo.GetAllSections();
        }

        // Get a section by its id
        public Section GetSectionById(int id)
        {
            return _sectionsRepo.GetSectionById(id);
        }

        // Create a new section
        public bool AddNewSection(Section section)
        {
            return _sectionsRepo.AddNewSection(section);
        }

        // Update an existing section
        public bool UpdateSection(Section section)
        {
            return _sectionsRepo.UpdateSection(section);
        }

        // Delete a section by id
        public bool DeleteSection(int id)
        {
            return _sectionsRepo.DeleteSection(id);
        }
    }
}
