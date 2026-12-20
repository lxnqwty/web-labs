<script setup>
import { items } from '../ticketsStore.js'
import { auth, clearSession } from '../auth.js'
import { logout as logoutRequest } from '../api/tickets.js'
import { useRouter } from 'vue-router'
const router = useRouter()
async function logout() {
  try { await logoutRequest() } catch {}
  finally { clearSession(); router.replace('/login') }
}
</script>
<template>
  <aside v-if="auth?.user" class="sidebar">
    <router-link class="brand" to="/"><span class="brand-mark">П</span><span><strong>Профиль</strong><small>цифровая среда студента</small></span></router-link>
    <p class="nav-caption">РАБОЧЕЕ ПРОСТРАНСТВО</p>
    <nav aria-label="Основная навигация">
      <router-link to="/" exact-active-class="active"><span>▤</span> Активности <b>{{ items.length }}</b></router-link>
      <router-link v-if="auth?.user?.role === 'Student'" to="/new" active-class="active"><span>＋</span> Добавить запись</router-link>
    </nav>
    <div class="sidebar-bottom">
      <div class="tip"><span>✦</span><strong>Ваши достижения</strong><p>Учебные, научные и проектные результаты в одном месте.</p></div>
      <div class="user-button"><span class="avatar">{{ auth?.user?.fullName?.slice(0, 1) || 'П' }}</span><span><strong>{{ auth?.user?.fullName }}</strong><small>{{ auth?.user?.role }}</small></span><button type="button" class="logout-button" @click="logout">Выйти</button></div>
    </div>
  </aside>
</template>
