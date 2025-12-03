import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '@/views/HomeView.vue'
// @ts-ignore
import DashboardView from '@/views/DashboardView.vue'
import CompareView from '@/views/CompareView.vue'
// @ts-ignore
import ForecastView from '@/views/ForecastView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/dashboard',
      name: 'dashboard',
      component: DashboardView,
    },
    { 
      path: '/compare', 
      name: 'compare', 
      component: CompareView 
    },
    { 
      path: '/forecast', 
      name: 'forecast', 
      component: ForecastView 
    },
  ],
})

export default router