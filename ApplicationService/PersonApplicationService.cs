using ApplicationService.Dtos.PersonDtos;
using Model.DomainModels;
using Model.ServiceModel;


namespace ApplicationService
{
    public class PersonApplicationService
    {
        private readonly PersonServiceModel _personServiceModel;//تعریف منبع 
        private int Id;

        public PersonApplicationService()
        {
            _personServiceModel = new PersonServiceModel();
        }

        #region [-GettAll-]
        public List<GetPersonDto> GetAll()
        {
            var Person = _personServiceModel.SelectAll();
            var getPersonDdtos = new List<GetPersonDto>();

            foreach (var item in Person)
            {
                var gpd = new GetPersonDto();

                {
                    gpd.Id = item.Id;
                    gpd.FirstName = item.FirstName;
                    gpd.LastName = item.LastName;
                }
                getPersonDdtos.Add(gpd);
            }
            return getPersonDdtos;
        }

        #endregion

        #region [-Post-]
        public void post(PostPersonDto postPersonDto)
        {
            var person = new Person();
            {
                person.FirstName = postPersonDto.FirstName;
                person.LastName = postPersonDto.LastName;
            }
            _personServiceModel.Insert(person);

        }

        #endregion
        
        #region [-Put-]
        public void put(PutPersonDto putPersonDto)
        {
            var person = _personServiceModel.SelectById(putPersonDto.Id);
            if (person != null)
            {
                person.FirstName = putPersonDto.FirstName;
                person.LastName = putPersonDto.LastName;

                _personServiceModel.Update(person);
            }
        }

        #endregion

        #region [-Delete-]
        public void Delete(int id)
        {
            _personServiceModel.Delete(id);
        }

        #endregion   
    }
}
