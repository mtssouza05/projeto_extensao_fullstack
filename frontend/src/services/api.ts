// src/services/api.ts
import axios from 'axios'

const api = axios.create({
  baseURL: 'http://localhost:7193/api/v1',
  timeout: 10000,
})

api.interceptors.response.use(
  response => response,
  error => {
    console.error('Erro de API:', error)
    return Promise.reject(error)
  }
)

export default api
