import React from 'react'
import './Product.css'

const Product =(products)=>{
  return(
      <div className = "card">
        <div>Product-ID:{products.product.id}</div> 
        <div>Product-Name : {products.product.name}</div>
        <div>Product-Price:{products.product.price}</div>
      </div>
  );

}
export default Product;