package com.example.examen2_124630113.data.repository

import com.example.examen2_124630113.data.local.TokenManager
import com.example.examen2_124630113.data.model.LoginRequest
import com.example.examen2_124630113.data.model.LoginResponse
import com.example.examen2_124630113.data.model.Resource
import com.example.examen2_124630113.data.network.ApiService
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

class AuthRepository(
    private val apiService: ApiService,
    private val tokenManager: TokenManager
) {
    suspend fun login(usuario: String, password: String): Resource<LoginResponse> {
        return withContext(Dispatchers.IO) {
            try {
                val response = apiService.login(LoginRequest(usuario, password))
                if (response.isSuccessful && response.body() != null) {
                    val loginResponse = response.body()!!
                    tokenManager.saveToken(loginResponse.token)
                    Resource.Success(loginResponse)
                } else if (response.code() == 401) {
                    Resource.Error("Credenciales inválidas. Por favor verifique su usuario y contraseña.")
                } else {
                    Resource.Error("Error en autenticación (${response.code()}): ${response.message()}")
                }
            } catch (e: Exception) {
                Resource.Error("Error de conexión: ${e.localizedMessage ?: "No se pudo conectar con el servidor"}")
            }
        }
    }

    fun logout() {
        tokenManager.clearToken()
    }

    fun isLoggedIn(): Boolean {
        return tokenManager.isLoggedIn()
    }
}
