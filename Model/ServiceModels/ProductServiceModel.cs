using Model.DomainModels;


namespace Model.ServiceModel
{
    public class ProductServiceModel
    {
        #region [-SelectAll-]
        public List<Product> SelectAll()
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    var product = context.Product.ToList();
                    return product;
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

        #endregion    }

        #region [-Insert-]
        public void Insert(Product product)
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    context.Add(product);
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
        public Product SelectById(int Id)
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    return context.Product.FirstOrDefault(p => p.Id == Id);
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
        public void Update(Product product)
        {
            using (var context = new Model.FinalProjectDbContext())
            {
                try
                {
                    context.Product.Update(product);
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
                    var product = context.Product.FirstOrDefault(p => p.Id == Id);
                    if (product != null)
                    {
                        context.Product.Remove(product);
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
        #endregion
    }
}

