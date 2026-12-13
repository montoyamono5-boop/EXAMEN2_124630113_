package com.example.examen2_124630113.data.network

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData

object SessionManager {
    private val _unauthorizedEvent = MutableLiveData<Boolean>()
    val unauthorizedEvent: LiveData<Boolean> get() = _unauthorizedEvent

    fun notifyUnauthorized() {
        _unauthorizedEvent.postValue(true)
    }

    fun resetUnauthorizedEvent() {
        _unauthorizedEvent.postValue(false)
    }
}
