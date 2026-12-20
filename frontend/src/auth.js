import { ref } from 'vue'

function read() {
  try {
    return JSON.parse(sessionStorage.getItem('web-labs-auth') || 'null')
  } catch {
    return null
  }
}

export const auth = ref(read())

export function setSession(user) {
  auth.value = { user }
  sessionStorage.setItem('web-labs-auth', JSON.stringify(auth.value))
}

export function clearSession() {
  auth.value = null
  sessionStorage.removeItem('web-labs-auth')
}
