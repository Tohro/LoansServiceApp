import { createRouter, createWebHistory } from 'vue-router'
import LoanListPage from '../pages/LoanListPage.vue'
import CreateLoanPage from '../pages/CreateLoanPage.vue'

const routes = [
    { path: '/', component: LoanListPage },
    { path: '/create', component: CreateLoanPage }
]

export default createRouter({
    history: createWebHistory(),
    routes
})