import { useState } from 'react'
import './App.css'
import Product from './Components/Product'

function App() {
  const [count, setCount] = useState(0)
  const Products = [
    {
      id: 1,
      name: "Mobile",
      price: 34000,
    },
    {
      id: 2,
      name: "Laptop",
      price: 67000,
    },
    {
      id:3,
      name:"console game",
      price:1200
    }
  ]

  return (
    <>
      <div className='product-container'>
        {Products.map(product => (
         <Product
           key={product.id}
           product={product}
           />
        ))}

      </div>
    </>
  )
}

export default App
