import axios from 'axios'

const BASE_URL = 'http://192.168.100.197:5000/api'

export const getLoans = () => axios.get(`${BASE_URL}/get`)
export const createLoan = (data) => axios.post(`${BASE_URL}/loans`, data)
export const changeLoanStatus = (number) => axios.post(`${BASE_URL}/change`, { number })
export const filterLoans = (filters) => axios.post(`${BASE_URL}/filter`, filters)