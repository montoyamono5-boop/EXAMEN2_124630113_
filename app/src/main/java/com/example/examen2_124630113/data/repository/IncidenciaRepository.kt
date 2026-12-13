package com.example.examen2_124630113.data.repository

import com.example.examen2_124630113.data.model.ActualizarIncidenciaRequest
import com.example.examen2_124630113.data.model.CrearIncidenciaRequest
import com.example.examen2_124630113.data.model.Incidencia
import com.example.examen2_124630113.data.model.Resource
import com.example.examen2_124630113.data.network.ApiService
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext

class IncidenciaRepository(private val apiService: ApiService) {

    suspend fun getIncidencias(): Resource<List<Incidencia>> {
        return withContext(Dispatchers.IO) {
            try {
                val response = apiService.getIncidencias()
                if (response.isSuccessful && response.body() != null) {
                    Resource.Success(response.body()!!)
                } else if (response.code() == 401) {
                    Resource.Error("Sesión expirada o no autorizada", isUnauthorized = true)
                } else {
                    Resource.Error("Error al obtener incidencias (${response.code()})")
                }
            } catch (e: Exception) {
                Resource.Error("Error de red: ${e.localizedMessage ?: "Imposible conectar con el servidor"}")
            }
        }
    }

    suspend fun createIncidencia(titulo: String, descripcion: String): Resource<Incidencia> {
        return withContext(Dispatchers.IO) {
            try {
                val response = apiService.createIncidencia(CrearIncidenciaRequest(titulo, descripcion))
                if (response.isSuccessful && response.body() != null) {
                    Resource.Success(response.body()!!)
                } else if (response.code() == 401) {
                    Resource.Error("Sesión no autorizada", isUnauthorized = true)
                } else {
                    Resource.Error("Error al crear incidencia (${response.code()})")
                }
            } catch (e: Exception) {
                Resource.Error("Error de red: ${e.localizedMessage ?: "No se pudo conectar"}")
            }
        }
    }

    suspend fun updateIncidencia(id: Int, titulo: String, descripcion: String, estado: String): Resource<Incidencia> {
        return withContext(Dispatchers.IO) {
            try {
                val response = apiService.updateIncidencia(id, ActualizarIncidenciaRequest(titulo, descripcion, estado))
                if (response.isSuccessful && response.body() != null) {
                    Resource.Success(response.body()!!)
                } else if (response.code() == 401) {
                    Resource.Error("Sesión no autorizada", isUnauthorized = true)
                } else {
                    Resource.Error("Error al actualizar incidencia (${response.code()})")
                }
            } catch (e: Exception) {
                Resource.Error("Error de red: ${e.localizedMessage ?: "No se pudo conectar"}")
            }
        }
    }

    suspend fun deleteIncidencia(id: Int): Resource<Unit> {
        return withContext(Dispatchers.IO) {
            try {
                val response = apiService.deleteIncidencia(id)
                if (response.isSuccessful) {
                    Resource.Success(Unit)
                } else if (response.code() == 401) {
                    Resource.Error("Sesión no autorizada", isUnauthorized = true)
                } else {
                    Resource.Error("Error al eliminar incidencia (${response.code()})")
                }
            } catch (e: Exception) {
                Resource.Error("Error de red: ${e.localizedMessage ?: "No se pudo conectar"}")
            }
        }
    }
}
