import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { auth, clearSession, setSession } from './auth.js'
import { getCurrentUser } from './api/tickets.js'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'activities', component: TicketList, meta: { title: 'Мои активности', requiresAuth: true } },
    { path: '/new', name: 'activity-new', component: TicketNew, meta: { title: 'Новая запись', requiresAuth: true, roles: ['Student'] } },
    { path: '/login', name: 'login', component: Login, meta: { title: 'Вход в систему' } },
  ],
  scrollBehavior: () => ({ top: 0 }),
})

let sessionValidated = false

router.beforeEach(async to => {
  if (auth.value?.user && !sessionValidated) {
    try {
      const result = await getCurrentUser()
      setSession(result.user)
    } catch {
      clearSession()
    }
    sessionValidated = true
  }

  const ok = Boolean(auth.value?.user)
  if (to.meta.requiresAuth && !ok) return { name: 'login', query: { redirect: to.fullPath } }
  if (to.name === 'login' && ok) return { name: 'activities' }
  if (to.meta.roles && !to.meta.roles.includes(auth.value?.user?.role))
    return ok ? { name: 'activities' } : { name: 'login' }
})

export default router
