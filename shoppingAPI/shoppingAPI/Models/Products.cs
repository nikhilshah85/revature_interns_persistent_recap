using System.Security.Cryptography.Xml;

namespace shoppingAPI.Models
{
    public class Products
    {
        //let us create a collection of products and we will have methods to perform crud operations on the product
        //we will do some validation before adding the product to the collection

        #region Properties
        public int productId { get; set; }
        public string productName { get; set; } = "";
        public string productCategory { get; set; } = "";
        public int productPrice { get; set; }
        public bool productIsInStock { get; set; }
        public int productAvailableQty { get; set; }
        #endregion

        #region Collection data
        static List<Products> products = new List<Products>()
        {
            new Products() { productId = 1,
                productName = "Laptop",
                productCategory = "Electronics",
                productPrice = 1000,
                productIsInStock = true,
                productAvailableQty = 10
            },
            new Products()
            {
                productId = 2,
                productName = "Mobile",
                productCategory = "Electronics",
                productPrice = 1000,
                productIsInStock = true,
                productAvailableQty = 10
            },
            new Products() {
                productId = 3,
                productName = "TV",
                productCategory = "Electronics",
                productPrice = 1000,
                productIsInStock = true,
                productAvailableQty = 10
            },
            new Products()
            {
                productId = 4,
                productName = "Camera",
                productCategory = "Electronics",
                productPrice = 1000,
                productIsInStock = true,
                productAvailableQty = 10
            },
            new Products(){
                  productId = 5,
                productName = "Pepsi",
                productCategory = "Cold-Drink",
                productPrice = 50,
                productIsInStock = false,
                productAvailableQty = 10

            }
        };
        #endregion

        #region CRUD Operations
        public  List<Products> GetAllProducts()
        {
            return products;
        }

        public  Products GetProductById(int id)
        {
            try
            {
                var p = products.Find(p => p.productId == id);
                if (p == null)
                {
                    throw new Exception("Product not found");
                }
                return p;
            }
            catch (Exception)
            {
                throw;
            }       

            
        }

        public string AddProduct(Products product)
        {
            //lots of formatting, validation, calculation, etc...
            if (product.productPrice < 25)
            { 
                    throw new Exception("Product price cannot be less than 25");
            }
            else
            { 
               products.Add(product);
                return "Product Added Successfully";
            }
        }
      
         public string DeleteProduct(int id)
        {
            var p = GetProductById(id);
            if (p == null)
            {
                throw new Exception("Product not found");
            }
            products.RemoveAll(p => p.productId == id);

            return "Product Deleted Successfully";
        }

        public string UpdateProduct(int id, Products product)
        { 
            var p = (from pr in products
                    where pr.productId == id
                    select pr).Single();

            if (p == null)
            {
                throw new Exception("Product not found");
            }

            p.productName = product.productName;
            p.productCategory = product.productCategory;
            p.productPrice = product.productPrice;
            p.productIsInStock = product.productIsInStock;
            p.productAvailableQty = product.productAvailableQty;
            return "Product Updated Successfully";
           
        }

        #endregion

    }
}

