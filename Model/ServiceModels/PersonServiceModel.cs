using Model.DomainModels;


namespace Model.ServiceModel
{
    public class PersonServiceModel
    {
        #region [-SelectAll-]
        public List<Person> SelectAll()
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    var Pepole = context.Person.ToList();
                    return Pepole;
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }

        #endregion

        #region [-Insert-]
        public void Insert(Person person)
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    context.Add(person);
                    context.SaveChanges();

                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }
                }
            }
        }

        #endregion

        #region [-SelectById-]
        public Person SelectById(int Id)
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    return context.Person.FirstOrDefault(p => p.Id == Id);
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }

                }
            }
        }

        #endregion

        #region [-Update-]
        public void Update(Person person)
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    context.Person.Update(person);
                    context.SaveChanges();
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    if (context != null)
                    { context.Dispose(); }
                }
            }
        }

        #endregion

        #region [-Delete-]
        public void Delete(int Id)
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    var person = context.Person.FirstOrDefault(p => p.Id == Id);
                    if (person != null)
                    {
                        context.Person.Remove(person);
                        context.SaveChanges();
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    if (context != null)
                    {
                        context.Dispose();
                    }

                }

            }
        }
    }
}

#endregion}


