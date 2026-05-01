import axios from 'axios'

const request = axios.create({
  baseURL: 'http://localhost:5115/api'
})

request.interceptors.request.use(config => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

request.interceptors.response.use(response => response.data)

export default request